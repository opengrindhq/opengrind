## Stack of saved totals

Read the string once from left to right. Keep three values: the total of the current group, the sign for the number being read, and the number itself. Digits build up the number, so 100 is one number. A plus or minus adds the finished number to the total, using its sign, and sets the sign for the next number.

An opening bracket starts a new group. Before that, the total and the sign in front of the group are pushed onto a stack, and both are reset. A closing bracket finishes the group: its last number is added, then the saved total is popped and combined with the group's value, multiplied by the sign that was saved with it.

Walk through `-(7 - 2) + 1`. The minus sets the sign to -1. The opening bracket saves (0, -1) and starts a fresh group. The 7 is added, then the minus takes off the 2, which is 5 inside the group. The closing bracket applies the saved sign: 0 plus (-1) times 5 is -5. The plus sets the sign for the next number, and the final 1 is added to the -5, which gives -4.

Every character is read once, so the time is O(n). The stack holds one entry per open bracket, so the space is O(n) in the worst case.
