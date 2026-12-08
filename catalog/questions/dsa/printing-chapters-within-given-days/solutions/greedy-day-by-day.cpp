#include <vector>
using namespace std;

class Solution {
public:
    bool canPrintAll(vector<int>& chapters, int limit, int days) {
        int used = 1;
        int current = 0;
        for (int pages : chapters) {
            if (pages > limit) return false;
            if (current + pages > limit) {
                used++;
                current = 0;
            }
            current += pages;
        }
        return used <= days;
    }
};
