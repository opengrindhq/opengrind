CREATE TABLE garden_takings (
  department TEXT NOT NULL,    -- name of the department, for example 'Plants'
  month_no   INTEGER NOT NULL, -- 1 for January up to 12 for December
  revenue    REAL NOT NULL,    -- takings in pounds for that department in that month
  PRIMARY KEY (department, month_no)
);
