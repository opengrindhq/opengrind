class Solution {
    public int minTimeToType(String word) {
        int total = 0;
        int pos = 0;
        for (char ch : word.toCharArray()) {
            int target = ch - 'a';
            int gap = Math.abs(target - pos);
            total += Math.min(gap, 26 - gap) + 1;
            pos = target;
        }
        return total;
    }
}
