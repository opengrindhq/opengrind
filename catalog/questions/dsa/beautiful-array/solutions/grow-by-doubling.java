class Solution {
    public int[] beautifulArray(int n) {
        List<Integer> arr = new ArrayList<>(List.of(1));
        while (arr.size() < n) {
            // Odd copies first, then even copies: a block of one parity never has a middle value from the other.
            List<Integer> next = new ArrayList<>();
            for (int x : arr) {
                if (2 * x - 1 <= n) next.add(2 * x - 1);
            }
            for (int x : arr) {
                if (2 * x <= n) next.add(2 * x);
            }
            arr = next;
        }
        int[] out = new int[n];
        for (int i = 0; i < n; i++) out[i] = arr.get(i);
        return out;
    }
}
