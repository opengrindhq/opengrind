CREATE TABLE wallets (
  wallet_id      INTEGER PRIMARY KEY,
  holder_name    TEXT NOT NULL,       -- name on the wallet; two wallets can share a name
  opening_credit REAL NOT NULL        -- credit the wallet started with, in pounds
);

CREATE TABLE transfers (
  transfer_id INTEGER PRIMARY KEY,
  from_wallet INTEGER NOT NULL,       -- wallet that sent the money
  to_wallet   INTEGER NOT NULL,       -- wallet that received the money
  amount      REAL NOT NULL           -- pounds moved, always above zero
);
