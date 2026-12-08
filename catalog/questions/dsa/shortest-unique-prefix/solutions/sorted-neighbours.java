class Solution {
    public List<String> shortestUniquePrefix(List<String> words) {
        int n = words.size();
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> words.get(a).compareTo(words.get(b)));
        String[] result = new String[n];
        for (int pos = 0; pos < n; pos++) {
            int i = order[pos];
            int shared = 0;
            if (pos > 0) {
                shared = Math.max(shared, sharedLength(words.get(order[pos - 1]), words.get(i)));
            }
            if (pos + 1 < n) {
                shared = Math.max(shared, sharedLength(words.get(i), words.get(order[pos + 1])));
            }
            result[i] = words.get(i).substring(0, shared + 1);
        }
        return new ArrayList<>(Arrays.asList(result));
    }

    private static int sharedLength(String a, String b) {
        int k = 0;
        while (k < a.length() && k < b.length() && a.charAt(k) == b.charAt(k)) {
            k++;
        }
        return k;
    }
}
