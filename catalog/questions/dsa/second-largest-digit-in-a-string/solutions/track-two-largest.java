class Solution {
    public int secondHighest(String s) {
        int largest = -1;
        int second = -1;
        for (char ch : s.toCharArray()) {
            if (!Character.isDigit(ch)) {
                continue;
            }
            int d = ch - '0';
            if (d > largest) {
                second = largest;
                largest = d;
            } else if (d < largest && d > second) {
                second = d;
            }
        }
        return second;
    }
}
