class Solution {
    public boolean canWin(String currentState) {
        int len = currentState.length();
        int[] score = new int[len + 1];
        for (int n = 2; n <= len; n++) {
            boolean[] reachable = new boolean[128];
            for (int i = 0; i + 2 <= n; i++) {
                reachable[score[i] ^ score[n - 2 - i]] = true;
            }
            int value = 0;
            while (reachable[value]) value++;
            score[n] = value;
        }

        int total = 0;
        int block = 0;
        for (char c : currentState.toCharArray()) {
            if (c == '+') {
                block++;
            } else {
                total ^= score[block];
                block = 0;
            }
        }
        total ^= score[block];
        return total != 0;
    }
}
