#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int copyBytes(vector<int>& src, vector<int>& dst) {
        size_t i = 0, j = 0;
        int avail = src[0], room = dst[0], copied = 0;
        while (i < src.size() && j < dst.size()) {
            int step = min(avail, room);
            copied += step;
            avail -= step;
            room -= step;
            if (avail == 0) {
                i++;
                if (i < src.size()) avail = src[i];
            }
            if (room == 0) {
                j++;
                if (j < dst.size()) room = dst[j];
            }
        }
        return copied;
    }
};
