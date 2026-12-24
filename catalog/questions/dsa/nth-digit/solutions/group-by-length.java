class Solution {
    public int findNthDigit(int n) {
        // The numbers with the same digit count form a group. The first is 1 to 9: nine numbers, one digit each.
        // The last group's size passes the int range, so the arithmetic is in long.
        long digits = 1, count = 9, start = 1;
        while (true) {
            long size = digits * count;  // positions the group takes
            if (n <= size) break;
            n -= size;  // now counted from the start of the next group
            digits++;
            count *= 10;
            start *= 10;
        }
        long ahead = n - 1;  // digits of the group that come before the wanted one
        long before = ahead / digits;  // whole numbers to pass
        int place = (int) (ahead % digits);  // digits of that number to pass
        long number = start + before;
        String text = String.valueOf(number);
        int digit = text.charAt(place) - '0';
        return digit;
    }
}
