class Solution {
    public String[] huffmanCodes(int[] freqs) {
        int n = freqs.length;
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> x[0] != y[0] ? Long.compare(x[0], y[0]) : Long.compare(x[1], y[1]));
        for (int i = 0; i < n; i++) {
            heap.add(new long[]{freqs[i], i});  // one piece per symbol
        }
        int[] left = new int[2 * n];
        int[] right = new int[2 * n];
        int nextId = n;  // ids below n are symbols, the rest are joins
        while (heap.size() > 1) {
            long[] first = heap.poll();
            long weightA = first[0];
            int a = (int) first[1];
            long[] second = heap.poll();
            long weightB = second[0];
            int b = (int) second[1];
            long joined = weightA + weightB;
            left[nextId] = a;
            right[nextId] = b;
            heap.add(new long[]{joined, nextId});
            nextId++;
        }
        String[] codes = new String[n];
        ArrayDeque<Integer> nodes = new ArrayDeque<>();
        ArrayDeque<String> paths = new ArrayDeque<>();
        nodes.push(nextId - 1);  // the last join is the root
        paths.push("");
        while (!nodes.isEmpty()) {
            int node = nodes.pop();
            String path = paths.pop();
            if (node < n) {
                codes[node] = path;
            } else {
                nodes.push(left[node]);
                paths.push(path + "0");
                nodes.push(right[node]);
                paths.push(path + "1");
            }
        }
        return codes;
    }
}
