import rw_api

with rw_api.Client(8888) as api:
        print("started")
        dir = 1
        #the example walks towards any existing danglefruit
        while True:
            try:
                api.get_lvl_objs()
                fruit_id = api.get_obj_type("DangleFruit")[0]
                px = api.get_player_info(0)["x2"]
                ox = api.get_obj_info(fruit_id)[0]
                if abs(ox - px) > 15:
                    if px < ox:
                        dir = 1
                    else:
                        dir = -1
                    api.set_p_inp(0,dir)
            except(ConnectionAbortedError):
                print("RW_API server aborted")
                break
            except(ConnectionError):
                print("RW_API server closed")
                break
        print("Example finished/stoppped")