#include <vector>
using namespace std;

class UploadPrefix {
    int n;
    int prefix;  // the answer so far; it never goes back
    vector<bool> uploaded;

public:
    UploadPrefix(int n) : n(n), prefix(0), uploaded(n + 2, false) {}

    void upload(int video) {
        uploaded[video] = true;
    }

    int longest() {
        // Only the video just past the prefix can extend it, and each video is passed once.
        while (prefix < n && uploaded[prefix + 1]) prefix++;
        return prefix;
    }
};
