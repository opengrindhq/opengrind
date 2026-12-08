class Solution {
    public List<List<String>> suggestedProducts(String[] products, String searchWord) {
        Arrays.sort(products);
        List<List<String>> answer = new ArrayList<>();
        for (int end = 1; end <= searchWord.length(); end++) {
            String prefix = searchWord.substring(0, end);
            List<String> found = new ArrayList<>();
            int i = lowerBound(products, prefix);
            while (i < products.length && found.size() < 3 && products[i].startsWith(prefix)) {
                found.add(products[i]);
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
            if (items[mid].compareTo(key) < 0) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
