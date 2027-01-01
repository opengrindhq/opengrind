class Solution {
    public int concatenateLargestDigits(int a, int b, int c) {
        String[] texts = {String.valueOf(a), String.valueOf(b), String.valueOf(c)};
        StringBuilder answer = new StringBuilder();
        for (String text : texts) {
            int best = 0;
            for (int i = 1; i < text.length(); i++) {
                if (text.charAt(i) > text.charAt(best)) best = i;
            }
            answer.append(text.charAt(best));
        }
        return Integer.parseInt(answer.toString());
    }
}
