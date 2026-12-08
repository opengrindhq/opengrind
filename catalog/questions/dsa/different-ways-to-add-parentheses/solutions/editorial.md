## Split at every operator

Any operator in the expression can be the last one performed. Once it is chosen, the expression splits into two smaller expressions, the part before it and the part after it, and each of those is worked out the same way.

So the method is: if the expression is a single number, its value is the answer. Otherwise, for every operator, take every value of the left part and every value of the right part, and combine each pair with that operator. Collect everything.

Take example 1, `1+2*3`. Split at the `+`: the left part is `1`, which gives 1, and the right part is `2*3`, which gives 6. That gives 1 + 6 = 7. Split at the `*`: the left part is `1+2`, which gives 3, and the right part is `3`, which gives 3. That gives 3 × 3 = 9. The answer is 7 and 9.

The time is O(n × C), where C is the Catalan number for the operators, since that is how many groupings there are. The space is the same, for the answer and the pieces built along the way.

## Remember each piece

The same piece of the expression can come up under many different splits. Each time, the values for it are the same. So keep a table of the values for each piece, keyed by where the piece starts and ends. The first time a piece is needed, work it out and store it. After that, read it from the table.

The steps are the same as before, so the bound stays O(n × C). The gain is that a repeated piece costs nothing the second time. With short expressions like the ones here, the difference is small, and the answer itself is what dominates the work.
