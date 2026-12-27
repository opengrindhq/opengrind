#include <unordered_set>
using namespace std;

class UploadPrefix {
    int n;
    unordered_set<int> uploaded;

public:
    UploadPrefix(int n) : n(n) {}

    void upload(int video) {
        uploaded.insert(video);
    }

    int longest() {
        int i = 0;
        while (i < n && uploaded.count(i + 1)) i++;
        return i;
    }
};
