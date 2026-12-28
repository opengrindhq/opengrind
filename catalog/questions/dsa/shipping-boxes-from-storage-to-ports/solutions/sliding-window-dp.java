class Solution {
    public int minTrips(int[][] boxes, int portsCount, int maxBoxes, int maxWeight) {
        int n = boxes.length;
        long[] weightBefore = new long[n + 1]; // weightBefore[b]: the weight of every box before box b
        int[] changes = new int[n]; // changes[b]: how many times the port changes from box 0 to box b
        for (int b = 0; b < n; b++) {
            weightBefore[b + 1] = weightBefore[b] + boxes[b][1];
            if (b > 0) {
                changes[b] = changes[b - 1] + (boxes[b][0] != boxes[b - 1][0] ? 1 : 0);
            }
        }
        int[] fewest = new int[n + 1]; // fewest[b]: the fewest trips that deliver every box before box b
        int[] price = new int[n]; // price[b]: what starting a load at box b costs, before the part every start pays
        int[] starts = new int[n]; // the starts still worth using, from head to tail, their prices rising
        int head = 0, tail = 0;
        int earliest = 0;
        for (int last = 0; last < n; last++) {
            price[last] = fewest[last] - changes[last];
            while (tail > head && price[starts[tail - 1]] >= price[last]) {
                tail--; // no cheaper than box last, and it stops fitting sooner
            }
            starts[tail++] = last;
            while (last - earliest + 1 > maxBoxes || weightBefore[last + 1] - weightBefore[earliest] > maxWeight) {
                earliest++;
            }
            while (starts[head] < earliest) {
                head++; // a load from here is over a limit, now and for every later box
            }
            int start = starts[head];
            fewest[last + 1] = price[start] + changes[last] + 2;
        }
        return fewest[n];
    }
}
