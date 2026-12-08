#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumBoxes(vector<int>& apple, vector<int>& capacity) {
        long long need = 0;
        for (int a : apple) need += a;
        vector<int> boxes = capacity;
        sort(boxes.rbegin(), boxes.rend());
        long long held = 0;
        int count = 0;
        for (int size : boxes) {
            if (held >= need) break;
            held += size;
            count++;
        }
        return count;
    }
};
