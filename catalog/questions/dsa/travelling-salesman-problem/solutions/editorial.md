## Try every order

Start the tour at city 0. Every tour is then city 0, an order of the other cities, and the leg back to city 0. Try every order, add up its legs, and keep the cheapest total. This is correct, but there are (N - 1) factorial orders. For 16 cities that is 15 factorial, about 1.3 trillion, so it only works for tiny inputs. Time O(N!*N), space O(N).

## Track visited sets

Many partial routes behave the same from here on. Two partial routes that start at city 0, have visited the same set of cities and stand in the same city can do exactly the same things next. Only the cheaper one is worth keeping.

So for every set of visited cities and every city you stand in, store the cheapest route that reaches that state. Start with the set holding only city 0, standing in city 0, at cost 0. To move on, pick an unvisited city and add the leg to it. When every city is visited, add the leg back to city 0 and take the smallest total.

Walk through example-1. Visiting cities 0 and 2 and standing in 2 costs 9. Move on to 3: the set 0, 2, 3 standing in 3 costs 9 + 8 = 17. Move on to 1: all four cities, standing in 1, costs 17 + 3 = 20. Close the tour: 20 + 1 = 21. That route, 0 to 2 to 3 to 1 and back, is the cheapest tour.

There are 2^N sets and N cities to stand in, and each state tries N next cities. Time O(2^N*N^2), space O(2^N*N). For 16 cities that is about 17 million steps and about a million stored costs.
