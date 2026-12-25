## Try every plan

The best city this week may be a bad place to stand next Monday. A dull week can be worth it, if it puts you where the good weeks are.

So the tempting shortcut fails: go wherever this week pays most. The picture below tries it on the fourth example. It ends with 9 days. The green trip gets 12.

<figure data-figure="greedy"></figure>

We can't judge a choice by its own week, so we follow every choice to the end. Ask one question: standing in this city on this Monday, what are the most days from here on? For each city you can be in this week, take its days plus the answer for the next Monday. Keep the largest.

Step through the picture. Each circle is a city on a Monday, and its answer is written above it. The bottom circles come after the last week, so their answer is 0. Watch for the two orange circles, which ask the same question.

<figure data-figure="every-plan"></figure>

This is correct, because every plan is one path down the tree. But a plan makes one choice each week, so with `n` cities and `k` weeks there can be n^k plans. Two cities joined both ways over 100 weeks already make 2^100. The time is O(n^k). The space is O(n · k), for the choices held open in each week.

## Keep the best total per city, week by week

What you can do next depends only on the city you are in and the week it is. It doesn't depend on how you got there.

So take two plans that are in the same city after the same week. They can do exactly the same things from here on. The one with fewer days so far can never catch up, and we can forget it. One number per city is enough: the best total of any plan that ends the week there.

Now go through the weeks once. Start with 0 for city 0 and a mark, -1, for every city not reached yet. Each week, take each city that has a total. Pass that total on to the same city and to every city it has a flight to, adding the days there. When two totals arrive at one city, keep the larger.

Step through the picture. The purple city is the one being left. An arrow shows the days added on the way to the new box. A box turns blue when the total that arrives is its best so far. In week 1, staying in city 1 loses to flying in from city 0. In week 2, staying there wins.

<figure data-figure="best-totals"></figure>

After the last week, the answer is the largest total, because the trip may end in any city. Solving each smaller question once and building on its answer is called dynamic programming.

### Why nothing is missed

Every plan is in some city after each week, by staying or by one flight, and both are passed on. A total is dropped only for a larger one in the same city and week. So the best plan's total is never lost to a smaller one.

Skip the cities still marked -1. If they counted as 0, a plan could begin in a city you can't get to. In `unreachable-city`, no flight goes to city 2. Its 7 days a week would then give 14, and the answer is 2.

### Cost

Each week looks at every pair of cities once, so the time is O(k · n²). That is a million small steps for 100 cities and 100 weeks. Only this Monday's totals and the new ones are kept, so the space is O(n).
