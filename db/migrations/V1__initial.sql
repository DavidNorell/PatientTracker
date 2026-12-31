CREATE TABLE titles (
  code VARCHAR(32) PRIMARY KEY
);
CREATE TABLE patient_statuses (
  code VARCHAR(32) PRIMARY KEY
);
CREATE TABLE providers (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  name VARCHAR(32)
);
CREATE TABLE diseases (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  name VARCHAR(32) NOT NULL,
  variant_name VARCHAR(32) NOT NULL,
  CONSTRAINT uq_diseases_name_variant UNIQUE (name, variant_name)
);
CREATE TABLE vaccines (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  name VARCHAR(32) NOT NULL,
  target_disease_id NUMBER REFERENCES diseases (id),
  provider_id NUMBER REFERENCES providers (id)
);
CREATE TABLE patients (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  first_name VARCHAR(80) NOT NULL,
  last_name VARCHAR(80) NOT NULL,
  patient_status VARCHAR(32) REFERENCES patient_statuses (code),
  email VARCHAR(120),
  phone VARCHAR(16),
  social_number VARCHAR(16),
  last_updated TIMESTAMP DEFAULT SYSTIMESTAMP NOT NULL,
  created_at TIMESTAMP DEFAULT SYSTIMESTAMP NOT NULL
);
CREATE TABLE employees (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  first_name VARCHAR(80) NOT NULL,
  last_name VARCHAR(80) NOT NULL,
  title_code VARCHAR(32) NOT NULL REFERENCES titles (code),
  superior_employee_id NUMBER REFERENCES employees (id),
  email VARCHAR(120),
  phone VARCHAR(16),
  social_number VARCHAR(16),
  created_at TIMESTAMP DEFAULT SYSTIMESTAMP NOT NULL
);
CREATE TABLE vaccinations (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  patient_id NUMBER REFERENCES patients (id),
  handler_id NUMBER REFERENCES employees (id),
  vaccine_id NUMBER REFERENCES vaccines (id),
  created_at TIMESTAMP DEFAULT SYSTIMESTAMP NOT NULL
);
INSERT INTO titles (code)
VALUES ('DOCTOR');
INSERT INTO titles (code)
VALUES ('SURGEON');
INSERT INTO titles (code)
VALUES ('NURSE');
INSERT INTO titles (code)
VALUES ('RECEPTIONIST');
INSERT INTO patient_statuses (code)
VALUES ('REGISTERED');
INSERT INTO patient_statuses (code)
VALUES ('SCHEDULED');
INSERT INTO patient_statuses (code)
VALUES ('IN_TREATMENT');
INSERT INTO patient_statuses (code)
VALUES ('DISCHARGED');
INSERT INTO patient_statuses (code)
VALUES ('DECEASED')
