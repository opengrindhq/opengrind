class Solution {
    private final List<String> everything = new ArrayList<>();

    public String getPermutation(int n, int k) {
        build(n, "", new boolean[n + 1]);
        return everything.get(k - 1);
    }

    private void build(int n, String text, boolean[] used) {
        if (text.length() == n) {
            everything.add(text);
            return;
        }
        // Smallest unused digit first, so the list comes out in order.
        for (int digit = 1; digit <= n; digit++) {
            if (used[digit]) continue;
            used[digit] = true;
            build(n, text + digit, used);
            used[digit] = false;
        }
    }
}
