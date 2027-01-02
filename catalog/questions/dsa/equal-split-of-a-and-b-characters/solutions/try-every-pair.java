class Solution {
    public int[] equalSplitCuts(String text) {
        int n = text.length();
        int totalA = countA(text);
        int halfA = totalA / 2;
        int halfB = (n - totalA) / 2;
        for (int i = 0; i <= n; i++) {
            for (int j = i + 1; j <= n; j++) {
                String piece = text.substring(i, j);
                int a = countA(piece);
                int b = piece.length() - a;
                if (a == halfA && b == halfB) return new int[]{i, j};
            }
        }
        return new int[0];
    }

    private int countA(String s) {
        int count = 0;
        for (int k = 0; k < s.length(); k++) {
            if (s.charAt(k) == 'a') count++;
        }
        return count;
    }
}
