#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numRabbits(vector<int>& answers) {
        vector<int> ordered = answers;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int total = 0;
        int i = 0;
        while (i < n) {
            int a = ordered[i];
            int j = i;
            while (j < n && ordered[j] == a) j++;
            int size = a + 1;  // the rabbit itself and its a others
            int count = j - i;
            int groups = (count + size - 1) / size;  // rounded up
            int rabbits = groups * size;
            total += rabbits;
            i = j;
        }
        return total;
    }
};
