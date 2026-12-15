-- Uncomment DROP TABLE if running this script more than once
-- Note: IF EXISTS sytnax requires Oracle Database 23ai or higher
-- DROP TABLE IF EXISTS EMPTABLE;

CREATE TABLE EMPTABLE (
    EMPNO NUMBER PRIMARY KEY,
    ENAME VARCHAR2(100)
);

INSERT INTO EMPTABLE(EMPNO, ENAME) VALUES (5,'John'); 
INSERT INTO INVALIDEMPTABLE(EMPNO, ENAME) VALUES (10, 'Max') RETURNING EMPNO INTO :param1; 
SELECT * FROM EMPTABLE WHERE ENAME = :param2; 
 
BEGIN 
:p_message := NVL(:p_message, '') || 'is an anonymous PL/SQL block.'; 
END; 
/ 