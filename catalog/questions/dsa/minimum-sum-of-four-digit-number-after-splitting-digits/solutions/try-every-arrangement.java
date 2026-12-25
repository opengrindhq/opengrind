class Solution {
    public int minimumSum(int num) {
        String digits = Integer.toString(num);
        int best = Integer.MAX_VALUE;
        for (int a = 0; a < 4; a++) {
            for (int b = 0; b < 4; b++) {
                for (int c = 0; c < 4; c++) {
                    if (a == b || a == c || b == c) continue;
                    int d = 6 - a - b - c;  // the one position left
                    String order = "" + digits.charAt(a) + digits.charAt(b) + digits.charAt(c) + digits.charAt(d);
                    for (int cut = 1; cut <= 3; cut++) {
                        // The digits before the cut make one number, and the rest make the other.
                        int new1 = Integer.parseInt(order.substring(0, cut));
                        int new2 = Integer.parseInt(order.substring(cut));
                        int total = new1 + new2;
                        best = Math.min(best, total);
                    }
                }
            }
        }
        return best;
    }
}
