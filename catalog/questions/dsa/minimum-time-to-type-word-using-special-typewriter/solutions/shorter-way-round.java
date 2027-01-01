class Solution {
    public int minTimeToType(String word) {
        int total = 0;
        int pos = 0;
        for (char ch : word.toCharArray()) {
            int target = ch - 'a';
            int gap = Math.abs(target - pos);
            int other = 26 - gap;
            int moves = Math.min(gap, other);
            total += moves + 1;
            pos = target;
        }
        return total;
    }
}
