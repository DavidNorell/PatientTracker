#!/bin/bash
sqlplus -s sys/"${ORACLE_PASSWORD}"@//localhost:1521/FREEPDB1 as sysdba <<< 'exit'
