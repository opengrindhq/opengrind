## Join the digits into a number

Turn the digits into one whole number, add one, and split the result back into digits. Python keeps numbers of any size, so this is correct, and at 100 digits it is quick.

The idea does not carry over to other languages, where a whole number has a fixed size and 20 or so digits already overflow it. So it is a fair first idea, but not the answer to give.

## Add one from the right and carry left

Look at the last digit. If it is below nine, add one and stop: no other digit changes. If it is nine, it becomes zero, and the same question moves one place left, because the one has to go somewhere.

Once the walk stops, the digits to its right are all zeros and the digit it stopped at has grown by one. If the walk never stops, every digit was nine, so the answer is one longer, with a one at the front and zeros after it.

Walking `[6, 9, 9]`: the last 9 becomes 0 and the walk moves left; the next 9 becomes 0 and the walk moves left; the 6 is below nine, so it becomes 7 and the walk stops. The answer is `[7, 0, 0]`.

This takes O(n) time, one pass over the digits. It uses only a constant amount of extra space when the digits can be changed in place.
