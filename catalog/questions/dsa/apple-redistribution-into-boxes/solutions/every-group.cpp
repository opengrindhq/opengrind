#include <vector>
using namespace std;

class Solution {
public:
    int minimumBoxes(vector<int>& apple, vector<int>& capacity) {
        long long need = 0;
        for (int a : apple) need += a;
        int m = capacity.size();
        for (int count = 1; count <= m; count++) {
            vector<int> group;
            for (int box = 0; box < count; box++) group.push_back(box);
            do {
                long long held = 0;
                for (int box : group) held += capacity[box];
                if (held >= need) return count;
            } while (nextGroup(group, m));
        }
        return m;
    }

private:
    // Moves group on to the next choice of the same number of boxes, or returns false after the last one.
    bool nextGroup(vector<int>& group, int m) {
        int count = group.size();
        int i = count - 1;
        while (i >= 0 && group[i] == m - count + i) i--;
        if (i < 0) return false;
        group[i]++;
        for (int j = i + 1; j < count; j++) group[j] = group[j - 1] + 1;
        return true;
    }
};
