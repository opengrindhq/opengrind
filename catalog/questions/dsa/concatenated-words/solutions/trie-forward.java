class Solution {
    public List<String> findAllConcatenatedWordsInADict(String[] words) {
        String[] byLength = words.clone();
        Arrays.sort(byLength, (a, b) -> a.length() - b.length());
        List<int[]> child = new ArrayList<>();
        List<Boolean> isEnd = new ArrayList<>();
        int[] root = new int[26];
        Arrays.fill(root, -1);
        child.add(root);
        isEnd.add(false);
        List<String> result = new ArrayList<>();
        for (String w : byLength) {
            int n = w.length();
            boolean[] reach = new boolean[n + 1];  // reach[i]: the first i letters split into words already in the tree
            reach[0] = true;
            for (int start = 0; start < n; start++) {
                if (!reach[start]) continue;
                int at = 0;
                for (int j = start; j < n; j++) {
                    at = child.get(at)[w.charAt(j) - 'a'];
                    if (at == -1) break;
                    if (isEnd.get(at)) reach[j + 1] = true;
                }
            }
            if (reach[n]) result.add(w);
            int node = 0;
            for (int j = 0; j < n; j++) {
                int c = w.charAt(j) - 'a';
                if (child.get(node)[c] == -1) {
                    int[] fresh = new int[26];
                    Arrays.fill(fresh, -1);
                    child.add(fresh);
                    isEnd.add(false);
                    child.get(node)[c] = child.size() - 1;
                }
                node = child.get(node)[c];
            }
            isEnd.set(node, true);
        }
        return result;
    }
}
