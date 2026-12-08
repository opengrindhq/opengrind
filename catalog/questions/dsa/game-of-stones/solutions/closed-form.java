class Solution {
    public String[] gameOfStones(int[] stones) {
        String[] answers = new String[stones.length];
        for (int i = 0; i < stones.length; i++) {
            answers[i] = stones[i] == 3 ? "Second" : "First";
        }
        return answers;
    }
}
