class Solution {
    public int[] checkoutConversionPermille(int[] sessionIds, int[] steps, int flowLength) {
        List<Set<Integer>> seen = new ArrayList<>();
        for (int s = 0; s < flowLength; s++) {
            seen.add(new HashSet<>());
        }
        for (int i = 0; i < steps.length; i++) {
            seen.get(steps[i]).add(sessionIds[i]);
        }
        int[] counts = new int[flowLength];
        for (int s = 0; s < flowLength; s++) {
            counts[s] = seen.get(s).size();
        }
        int[] result = new int[flowLength - 1];
        for (int i = 0; i + 1 < flowLength; i++) {
            result[i] = counts[i] == 0 ? 0 : 1000 * counts[i + 1] / counts[i];
        }
        return result;
    }
}
