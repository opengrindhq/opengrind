class Solution {
    public int findNthDigit(int n) {
        long position = 0;  // digits written so far
        int number = 0;
        while (true) {
            number++;
            String text = String.valueOf(number);
            long end = position + text.length();  // the position of this number's last digit
            if (end >= n) {
                return text.charAt((int) (n - position - 1)) - '0';
            }
            position = end;
        }
    }
}
