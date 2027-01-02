#include <vector>
using namespace std;

class Solution {
public:
    vector<int> langford(int n) {
        if (n % 4 != 0 && n % 4 != 3) return {-1};
        vector<int> slots(2 * n, 0);
        if (place(slots, n)) return slots;
        return {-1};
    }

private:
    bool place(vector<int>& slots, int k) {
        if (k == 0) return true;
        int size = slots.size();
        for (int start = 0; start < size - k - 1; start++) {
            int second = start + k + 1;
            if (slots[start] == 0 && slots[second] == 0) {
                slots[start] = slots[second] = k;
                if (place(slots, k - 1)) return true;
                slots[start] = slots[second] = 0;
            }
        }
        return false;
    }
};
