class Solution {
    public int calculateScore(String[] instructions, int[] values) {
        int n = instructions.length;
        boolean[] visited = new boolean[n];
        int score = 0;
        int i = 0;
        while (i >= 0 && i < n && !visited[i]) {
            visited[i] = true;
            String action = instructions[i];
            int value = values[i];
            if (action.equals("add")) {
                score += value;
                i++;
            } else {
                i += value;
            }
        }
        return score;
    }
}
