class Solution {
    public int[] checkoutConversionPermille(int[] sessionIds, int[] steps, int flowLength) {
        int[] reached = new int[flowLength];
        for (int i = 0; i < steps.length; i++) {
            int session = sessionIds[i], step = steps[i];
            boolean repeat = false;
            for (int earlier = 0; earlier < i; earlier++) {
                if (sessionIds[earlier] == session && steps[earlier] == step) {
                    repeat = true;
                    break;
                }
            }
            if (!repeat) {
                reached[step]++;
            }
        }
        int[] rates = new int[flowLength - 1];
        for (int start = 0; start + 1 < flowLength; start++) {
            int here = reached[start];
            int following = reached[start + 1];
            rates[start] = here == 0 ? 0 : 1000 * following / here;
        }
        return rates;
    }
}
