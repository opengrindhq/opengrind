#include <vector>
using namespace std;

class Allocator {
public:
    Allocator(int n) : owner(n, 0) {}

    int allocate(int size, int mId) {
        int run = 0;
        for (int i = 0; i < (int)owner.size(); i++) {
            run = owner[i] == 0 ? run + 1 : 0;
            if (run == size) {
                int start = i - size + 1;
                for (int j = start; j <= i; j++) owner[j] = mId;
                return start;
            }
        }
        return -1;
    }

    int freeMemory(int mId) {
        int freed = 0;
        for (int i = 0; i < (int)owner.size(); i++)
            if (owner[i] == mId) {
                owner[i] = 0;
                freed++;
            }
        return freed;
    }

private:
    vector<int> owner;  // 0 means the unit is free
};
