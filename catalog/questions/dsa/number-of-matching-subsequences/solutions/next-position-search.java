class Solution {
    public int numMatchingSubseq(String s, String[] words) {
        // Where each letter sits in s, in order.
        List<List<Integer>> positions = new ArrayList<>();
        for (int c = 0; c < 26; c++) {
            positions.add(new ArrayList<>());
        }
        for (int i = 0; i < s.length(); i++) {
            positions.get(s.charAt(i) - 'a').add(i);
        }

        int count = 0;
        for (String word : words) {
            int at = -1;
            boolean found = true;
            for (char ch : word.toCharArray()) {
                List<Integer> spots = positions.get(ch - 'a');
                int k = firstAfter(spots, at);
                if (k == spots.size()) {
                    found = false;
                    break;
                }
                at = spots.get(k);
            }
            if (found) {
                count++;
            }
        }
        return count;
    }

    // The place in spots of the first value above at, or spots.size() when there is none.
    private int firstAfter(List<Integer> spots, int at) {
        int low = 0;
        int high = spots.size();
        while (low < high) {
            int mid = (low + high) / 2;
            if (spots.get(mid) <= at) {
                low = mid + 1;
            } else {
                high = mid;
            }
        }
        return low;
    }
}
