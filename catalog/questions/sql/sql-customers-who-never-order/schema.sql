CREATE TABLE riders (
  rider_id   INTEGER PRIMARY KEY,
  rider_name TEXT NOT NULL
);

CREATE TABLE rentals (
  rental_id  INTEGER PRIMARY KEY,
  rider_id   INTEGER,      -- rider who took the bike; NULL when taken out without signing in
  rented_on  TEXT NOT NULL -- day of the rental, 'YYYY-MM-DD'
);
