class Solution {
    public String maximumTime(String time) {
        char[] digits = time.toCharArray();
        for (int place : new int[] {0, 1, 3, 4}) {
            if (digits[place] != '?') {
                continue;
            }
            // The largest digit here that can still end up in a real time.
            int largest = 9;
            if (place == 0) {
                // A first hour digit of 2 needs a second one of 0 to 3, or one that is still hidden.
                largest = (digits[1] == '?' || digits[1] <= '3') ? 2 : 1;
            } else if (place == 1) {
                largest = digits[0] == '2' ? 3 : 9;
            } else if (place == 3) {
                largest = 5;
            }
            digits[place] = (char) ('0' + largest);
        }
        return new String(digits);
    }
}
