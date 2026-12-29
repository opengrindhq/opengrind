## Try all sixteen values

There are 16 choices for each pair, so there are 16 × 16 × 16 = 4,096 tidy colors. Measuring the distance to every one would work. We can do far less.

The distance is a sum of three squares, one for each channel (red, green or blue). Changing the red pair changes only the red square. So the best red, the best green and the best blue can be found apart, and together they give the smallest sum.

That leaves 16 values to try for each channel. A digit `d` written twice is worth `d × 16 + d`, which is `17 × d`. So the values are 0, 17, 34 and so on up to 255. We don't need to square the gaps, because the smallest gap also has the smallest square.

The picture below runs this on `#8D7E6F`. Each step fills one channel's column of gaps. Watch the green cell, the smallest gap.

<figure data-figure="try-all"></figure>

The blue channel holds a surprise. `6F` starts with a 6, yet 7 is the closest digit: `6F` is 111, which is 9 away from 102 and only 8 away from 119. Writing the first digit twice would get it wrong.

### Cost

Each color takes 3 × 16 = 48 gaps, whatever the color is. That is O(1) time and O(1) space. It is fast enough. Still, most of those gaps are plainly too big, and we can go straight to the right value.

## Round each channel

The allowed values are evenly spaced, 17 apart. So finding the closest one is rounding, the same as rounding a price to the nearest ten.

Put the numbers in columns of 17, with an allowed value at the top of each. A number 0 to 8 below the top is closest to that top. A number 9 to 16 below it is at most 8 away from the top of the next column.

Now add 8. The first kind of number stays in its column, because 8 + 8 is 16. The second kind crosses into the next column, because 9 + 8 is 17. Either way, the column we land in has the value we want at its top.

Dividing by 17 and dropping the remainder gives the column's number, `k`. It is also the digit to write twice.

The picture below runs the same color. The first two channels stay in their columns. Watch the third one cross.

<figure data-figure="add-eight"></figure>

### Why it's correct

Two neighbouring values are 17 apart, and 17 is odd. No whole number sits exactly halfway, so there is never a tie. Each channel gets its one closest value, and the three parts of the distance are each as small as they can be.

The top end is safe too. The largest channel is 255, and 255 + 8 = 263 is still in column 15, so we never write a digit past `F`.

The common slip is to divide by 17 without adding 8. That always rounds down. On `#0F1F2F` it returns `#001122`, but the answer is `#112233`.

### Cost

Each of the three channels takes one addition, one division and one multiplication. That is O(1) time and O(1) space.
