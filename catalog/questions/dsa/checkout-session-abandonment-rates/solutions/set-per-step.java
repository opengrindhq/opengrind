class Solution {
    public int[] checkoutConversionPermille(int[] sessionIds, int[] steps, int flowLength) {
        List<Set<Integer>> seen = new ArrayList<>();
        for (int step = 0; step < flowLength; step++) {
            seen.add(new HashSet<>());
        }
        for (int i = 0; i < steps.length; i++) {
            int session = sessionIds[i], step = steps[i];
            // A set keeps one copy, so a repeat changes nothing.
            seen.get(step).add(session);
        }
        int[] rates = new int[flowLength - 1];
        for (int start = 0; start + 1 < flowLength; start++) {
            int here = seen.get(start).size();
            int following = seen.get(start + 1).size();
            rates[start] = here == 0 ? 0 : 1000 * following / here;
        }
        return rates;
    }
}
