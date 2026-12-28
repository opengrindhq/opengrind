class Solution {
    public int[] beautifulArray(int n) {
        List<Integer> arr = new ArrayList<>(List.of(1));
        while (arr.size() < n) {
            // Both copies keep the order of arr, so neither has a number halfway between two others.
            List<Integer> odds = new ArrayList<>();
            List<Integer> evens = new ArrayList<>();
            for (int x : arr) {
                odds.add(2 * x - 1);
                evens.add(2 * x);
            }
            // Halfway between an odd and an even number is never whole, so the two blocks can sit side by side.
            arr = new ArrayList<>();
            for (int v : odds) {
                if (v <= n) arr.add(v);
            }
            for (int v : evens) {
                if (v <= n) arr.add(v);
            }
        }
        int[] out = new int[n];
        for (int i = 0; i < n; i++) out[i] = arr.get(i);
        return out;
    }
}
