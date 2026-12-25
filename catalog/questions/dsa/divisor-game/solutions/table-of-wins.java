class Solution {
    public boolean divisorGame(int n) {
        boolean[] wins = new boolean[n + 1];
        for (int number = 2; number <= n; number++) {
            for (int take = 1; take < number; take++) {
                if (number % take == 0) {
                    int left = number - take;
                    if (!wins[left]) {
                        wins[number] = true;
                        break;
                    }
                }
            }
        }
        return wins[n];
    }
}
