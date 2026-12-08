#include <unordered_set>
using namespace std;

class StreamSet {
public:
    StreamSet() {}
    void add(int value) { seen.insert(value); }
    bool contains(int value) { return seen.count(value) > 0; }
private:
    unordered_set<int> seen;
};
