class Solution {
    public String[] huffmanCodes(int[] freqs) {
        int n = freqs.length;
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> x[0] != y[0] ? Long.compare(x[0], y[0]) : Long.compare(x[1], y[1]));
        for (int i = 0; i < n; i++) {
            heap.add(new long[]{freqs[i], i});
        }
        int[] left = new int[2 * n];
        int[] right = new int[2 * n];
        int next = n;
        while (heap.size() > 1) {
            long[] a = heap.poll();
            long[] b = heap.poll();
            left[next] = (int) a[1];
            right[next] = (int) b[1];
            heap.add(new long[]{a[0] + b[0], next});
            next++;
        }
        String[] codes = new String[n];
        ArrayDeque<Integer> nodes = new ArrayDeque<>();
        ArrayDeque<String> paths = new ArrayDeque<>();
        nodes.push(next - 1);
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
