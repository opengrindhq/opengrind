class Solution {
    public int[] exclusiveTime(int n, String[] logs) {
        long[] times = new long[n];
        int[] running = new int[logs.length];
        int top = 0;
        long free = 0;  // the first time not yet charged to any call
        for (String log : logs) {
            String[] parts = log.split(":");
            int fid = Integer.parseInt(parts[0]);
            long t = Long.parseLong(parts[2]);
            if (parts[1].equals("start")) {
                if (top > 0) {
                    int owner = running[top - 1];
                    long charged = t - free;
                    times[owner] += charged;
                }
                running[top++] = fid;
                free = t;
            } else {
                int owner = running[--top];
                long charged = t - free + 1;
                times[owner] += charged;
                free = t + 1;
            }
        }
        int[] result = new int[n];
        for (int i = 0; i < n; i++) result[i] = (int) times[i];
        return result;
    }
}
