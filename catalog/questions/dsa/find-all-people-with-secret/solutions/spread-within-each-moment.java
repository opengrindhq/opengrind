class Solution {
    public int[] findAllPeople(int n, int[][] meetings, int firstPerson) {
        boolean[] knows = new boolean[n];
        knows[0] = true;
        knows[firstPerson] = true;
        int[][] sorted = meetings.clone();
        Arrays.sort(sorted, (a, b) -> Integer.compare(a[2], b[2]));
        int start = 0;
        while (start < sorted.length) {
            int moment = sorted[start][2];
            int end = start;
            while (end < sorted.length && sorted[end][2] == moment) {
                end++;
            }
            // The meetings at one moment form a graph. The secret spreads from everyone who already knows it.
            Map<Integer, List<Integer>> graph = new HashMap<>();
            for (int i = start; i < end; i++) {
                graph.computeIfAbsent(sorted[i][0], key -> new ArrayList<>()).add(sorted[i][1]);
                graph.computeIfAbsent(sorted[i][1], key -> new ArrayList<>()).add(sorted[i][0]);
            }
            Deque<Integer> stack = new ArrayDeque<>();
            for (int person : graph.keySet()) {
                if (knows[person]) {
                    stack.push(person);
                }
            }
            while (!stack.isEmpty()) {
                int person = stack.pop();
                for (int other : graph.get(person)) {
                    if (!knows[other]) {
                        knows[other] = true;
                        stack.push(other);
                    }
                }
            }
            start = end;
        }
        int count = 0;
        for (boolean known : knows) {
            if (known) {
                count++;
            }
        }
        int[] result = new int[count];
        int index = 0;
        for (int person = 0; person < n; person++) {
            if (knows[person]) {
                result[index++] = person;
            }
        }
        return result;
    }
}
