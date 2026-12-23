class Solution {
    public List<List<String>> suggestedProducts(String[] products, String searchWord) {
        String[] ordered = products.clone();
        Arrays.sort(ordered);
        List<List<String>> answer = new ArrayList<>();
        for (int end = 1; end <= searchWord.length(); end++) {
            String prefix = searchWord.substring(0, end);
            int start = lowerBound(ordered, prefix);
            List<String> found = new ArrayList<>();
            int i = start;
            while (i < ordered.length && found.size() < 3 && ordered[i].startsWith(prefix)) {
                found.add(ordered[i]);
                i++;
            }
            answer.add(found);
        }
        return answer;
    }

    private int lowerBound(String[] items, String key) {
        int lo = 0, hi = items.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            String value = items[mid];
            if (value.compareTo(key) < 0) lo = mid + 1;  // mid and every name before it are smaller than key
            else hi = mid;  // mid and every name after it are not smaller
        }
        return lo;
    }
}
