class Solution {
    public int fillCups(int[] amount) {
        int total = amount[0] + amount[1] + amount[2];
        int biggest = Math.max(amount[0], Math.max(amount[1], amount[2]));
        int half = (total + 1) / 2;
        int seconds = Math.max(biggest, half);
        return seconds;
    }
}
