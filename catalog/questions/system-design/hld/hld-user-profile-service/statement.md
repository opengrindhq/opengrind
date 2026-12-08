Design a service that stores and serves user profiles, such as name, photo, bio, and settings. Other parts of the product read profiles constantly, while people update their own profile far less often.

The system must grow to around 100 million users without slowing down reads or losing any update. Walk me through how profiles are stored and partitioned across machines, how reads are kept fast and cached, how updates stay consistent when the same profile is changed from several places, and how the service keeps working when a machine or a data center fails.
