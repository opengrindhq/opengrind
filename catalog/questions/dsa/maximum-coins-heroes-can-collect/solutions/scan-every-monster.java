class Solution {
    public int[] maxCoins(int[] heroes, int[] monsters, int[] coins) {
        int[] answer = new int[heroes.length];
        for (int j = 0; j < heroes.length; j++) {
            int hero = heroes[j];
            int total = 0;
            for (int i = 0; i < monsters.length; i++) {
                int power = monsters[i], reward = coins[i];
                if (power <= hero) total += reward;
            }
            answer[j] = total;
        }
        return answer;
    }
}
