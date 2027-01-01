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
        for (int step = 0; step + 1 < flowLength; step++) {
            int here = seen.get(step).size();
            int following = seen.get(step + 1).size();
            rates[step] = here == 0 ? 0 : 1000 * following / here;
        }
        return rates;
    }
}
