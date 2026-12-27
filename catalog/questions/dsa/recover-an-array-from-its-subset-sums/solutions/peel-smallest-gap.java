class Solution {
    public int[] recoverArray(int n, int[] sums) {
        long[] current = new long[sums.length];
        for (int i = 0; i < sums.length; i++) current[i] = sums[i];
        Arrays.sort(current);
        int[] answer = new int[n];
        for (int step = 0; step < n; step++) {
            // The two smallest sums differ by the size of one entry.
            long gap = current[1] - current[0];
            Map<Long, Integer> counts = new HashMap<>(); // copies of each sum that have no partner yet
            for (long s : current) counts.merge(s, 1, Integer::sum);
            List<Long> smaller = new ArrayList<>();
            List<Long> larger = new ArrayList<>();
            for (long s : current) {
                if (counts.getOrDefault(s, 0) == 0) continue; // already the partner of a smaller sum
                long partner = s + gap;
                counts.put(s, counts.get(s) - 1);
                counts.put(partner, counts.getOrDefault(partner, 0) - 1);
                smaller.add(s);
                larger.add(partner);
            }
            // The half that holds 0, the empty subset's sum, leaves the entry out.
            List<Long> next;
            if (smaller.contains(0L)) {
                answer[step] = (int) gap;
                next = smaller;
            } else {
                answer[step] = (int) -gap;
                next = larger;
            }
            current = new long[next.size()];
            for (int i = 0; i < next.size(); i++) current[i] = next.get(i);
        }
        return answer;
    }
}
