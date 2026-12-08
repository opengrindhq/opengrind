class Solution {
    public String largestTimeFromDigits(int[] arr) {
        String best = "";
        for (int a = 0; a < 4; a++) {
            for (int b = 0; b < 4; b++) {
                for (int c = 0; c < 4; c++) {
                    for (int d = 0; d < 4; d++) {
                        if (a == b || a == c || a == d || b == c || b == d || c == d) {
                            continue;
                        }
                        int hour = 10 * arr[a] + arr[b];
                        int minute = 10 * arr[c] + arr[d];
                        if (hour < 24 && minute < 60) {
                            String text = String.format("%02d:%02d", hour, minute);
                            if (text.compareTo(best) > 0) {
                                best = text;
                            }
                        }
                    }
                }
            }
        }
        return best;
    }
}
