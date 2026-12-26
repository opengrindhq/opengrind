class Solution {
    public int divisorSubstrings(int num, int k) {
        String digits = Integer.toString(num);
        int count = 0;
        for (int start = 0; start + k <= digits.length(); start++) {
            int piece = Integer.parseInt(digits.substring(start, start + k));
            if (piece != 0) {
                int remainder = num % piece;
                if (remainder == 0) {
                    count++;
                }
            }
        }
        return count;
    }
}
