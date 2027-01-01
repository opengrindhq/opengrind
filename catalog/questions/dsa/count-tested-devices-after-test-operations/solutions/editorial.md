## Drain every later device

A device can start with plenty of battery and still be empty when its turn comes. So the starting number alone doesn't say whether it is tested.

The simplest way is to act out the rules on a copy of the batteries. Go from left to right. When a device has battery left, count its test, then take one percent from every device after it. A battery already at zero stays there.

The picture below walks the fourth example, one device at a time. Watch the tinted cells in the grid: they are the batteries each test had to go through.

<figure data-figure="drain-later"></figure>

The answer is 3. Device 2 started empty, and devices 3 and 5 were drained before the scan reached them.

This follows the rules exactly, so it is correct. But each test passes over the whole rest of the row. That is O(n²) time. The copy of the batteries takes O(n) space. With 100 devices that is at most 4,950 small updates, which is fast enough. Still, we can avoid all of them.

## Count the tests run so far

Look at what one test does. It takes the same one percent from every device still ahead. So there is no need to change each battery. One number holds the whole drain: how many tests have run.

When the scan reaches a device, compare its starting battery with that number. If the battery is larger, some is left: the device is tested, and the number goes up by one. Otherwise the battery ran out, or was never there, and the device is skipped.

The picture below gives each device a % box for each percent it starts with. Each test shades one more row, across all the devices ahead. Watch for a device that still has an unshaded % box when the scan reaches it.

<figure data-figure="shared-drain"></figure>

The tests go to the same three devices as before, and no battery was rewritten. A single count that moves along with the scan like this is often called a running counter.

### Why it is correct

Take a device that started with more battery than the number of tests run. Every one of those tests took one percent from it, and it never reached zero. So what is left is exactly the difference, and it is above zero.

Now take a device whose start is at or below that number. It lost one percent at a time until it was empty, and then stayed at zero. The subtraction may give a number below zero, while the real battery is zero. Both mean "skip", so the code never has to stop at zero.

The comparison must be strict. On `[2, 2, 2, 2]`, the third device has lost both its percents. Testing it because `2 - 2` is "at least zero" gives 3, but the answer is 2.

Only tests drain. A skipped device must leave the count alone. On `[0, 3, 0, 3]`, subtracting a device's position instead of the tests run gives 1, but the answer is 2.

### Cost

Each device takes one subtraction and one comparison, so this is O(n) time. We keep only the count, so it is O(1) space.
