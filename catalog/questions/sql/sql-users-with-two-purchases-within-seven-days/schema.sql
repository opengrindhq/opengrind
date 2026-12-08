CREATE TABLE ferry_tickets (
  ticket_id  INTEGER PRIMARY KEY,
  rider      TEXT NOT NULL,      -- name of the person who bought the ticket
  bought_on  TEXT NOT NULL,      -- purchase day, 'YYYY-MM-DD'; several tickets can share a day
  fare       REAL NOT NULL       -- pounds paid for the ticket
);
