#include <unordered_map>
#include <vector>
using namespace std;

class FirstUnique {
    vector<int> line;  // every value in arrival order

public:
    FirstUnique(vector<int>& nums) : line(nums) {}

    int showFirstUnique() {
        unordered_map<int, int> counts;
        for (int value : line) counts[value]++;
        for (size_t i = 0; i < line.size(); i++) {
            if (counts[line[i]] == 1) return line[i];
        }
        return -1;
    }

    void add(int value) {
        line.push_back(value);
    }
};
