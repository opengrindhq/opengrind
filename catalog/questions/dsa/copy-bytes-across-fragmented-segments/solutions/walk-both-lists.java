class Solution {
    public int copyBytes(int[] src, int[] dst) {
        int i = 0, j = 0;
        int avail = src[0], room = dst[0], copied = 0;
        while (i < src.length && j < dst.length) {
            int step = Math.min(avail, room);
            copied += step;
            avail -= step;
            room -= step;
            if (avail == 0) {
                i++;
                if (i < src.length) avail = src[i];
            }
            if (room == 0) {
                j++;
                if (j < dst.length) room = dst[j];
            }
        }
        return copied;
    }
}
