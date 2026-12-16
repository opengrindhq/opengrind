Design the ticket booking of one cinema. It runs shows, and each show has its own seats in lettered rows. A buyer picks some seats and holds them for a few minutes while they pay. Nobody else may take a held seat until the hold is paid for, given back or runs out, and a paid seat is never sold again unless its booking is cancelled.

A hold takes every seat asked for, or none. Seats have kinds, each show sets a price for each kind, and a buyer who has paid keeps that price. A paid booking can also move to other seats, in one step or not at all.

Say which classes you would write, how a hold ends, where a new kind of seat or a new price rule goes, and how a booking is cancelled or changed without leaving a seat stuck.

Your code stands behind one class, `Cinema`, made with the number of minutes a hold lasts. Every call that depends on the time is given it, as a whole number of minutes. Ids are text, `H-1` for a hold and `B-1` for a booking. Nothing throws: a request that can't be met changes nothing, and answers with an empty string, an empty list, false, 0 or -1.
