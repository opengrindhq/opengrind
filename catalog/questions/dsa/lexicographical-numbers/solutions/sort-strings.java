import java.util.Arrays;

class Solution {
    public int[] lexicalOrder(int n) {
        String[] texts = new String[n];
        for (int number = 1; number <= n; number++) texts[number - 1] = String.valueOf(number);
        Arrays.sort(texts);
        int[] out = new int[n];
        for (int i = 0; i < n; i++) out[i] = Integer.parseInt(texts[i]);
        return out;
    }
}
