-- Insert one clinic
INSERT INTO tblClinicMst
    (ClinicCode, Name, ClinicType, Address, City, State, Postcode, Phone, PanelSince, RecStatus)
VALUES
    ('CL0001', 'Klinik Kesihatan Ampang', 'GP',
     '1 Jalan Ampang', 'Ampang', 'Selangor', '68000', '60392130103',
     '2024-01-15', 'A');

-- Read it back
SELECT * FROM tblClinicMst;