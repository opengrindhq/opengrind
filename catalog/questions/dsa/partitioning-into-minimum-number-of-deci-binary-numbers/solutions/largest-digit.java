class Solution {
    public int minPartitions(String n) {
        char best = '0';
        for (char c : n.toCharArray()) best = (char) Math.max(best, c);
        return best - '0';
    }
}
